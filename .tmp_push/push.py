#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""`.save` —— 把 E:\\SteamACC 的代码进度推送到私有仓库 Alan-frankie/STEAMACC。

策略：
  1. 优先走 git（正常网络下最快）；
  2. git 推不上去（代理挡 CONNECT）时，退化为 GitHub Git Data API：
     只上传变化的文件，用远程 head 作为父提交，保证远程历史连续。
  3. 全程不碰 tools/、output/、artifacts/、*.exe 与密钥文件（见 .gitignore）。

用法：python tools/save_to_github.py [提交说明]
"""
import base64
import datetime
import tempfile
import io
import json
import os
import subprocess
import sys

REPO = "Alan-frankie/SteamAccountManager"
BRANCH = "main"
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
API_IPS = ["20.205.243.168", "140.82.113.5", "20.205.243.166"]


def run(cmd, **kw):
    return subprocess.run(cmd, cwd=ROOT, capture_output=True, text=True,
                          encoding="utf-8", errors="replace", **kw)


def token():
    out = subprocess.run(["git", "credential", "fill"],
                         input="protocol=https\nhost=github.com\n\n",
                         capture_output=True, text=True, encoding="utf-8").stdout
    for line in out.splitlines():
        if line.startswith("password="):
            return line[len("password="):]
    sys.exit("取不到 GitHub 凭据")


TOKEN = token()


def call(method, path, payload=None):
    """调用 GitHub API；直连真实 IP（本地代理对 api.github.com 返回 502）。"""
    data = None
    if payload is not None:
        data = json.dumps(payload, ensure_ascii=False)
    tmp_path = None
    if data is not None and len(data) > 1_000_000:
        # 大请求体必须走临时文件：Windows 下 stdin 管道会被截断，GitHub 会返回 401
        fd, tmp_path = tempfile.mkstemp(suffix=".json")
        with io.open(fd, "w", encoding="utf-8") as fh:
            fh.write(data)
    last = ""
    for ip in API_IPS:
        cmd = ["curl", "--noproxy", "*", "--ssl-no-revoke",
               "--resolve", "api.github.com:443:" + ip,
               "-s", "-m", "300", "-X", method,
               "-H", "Authorization: token " + TOKEN,
               "-H", "User-Agent: wb-save",
               "-H", "Accept: application/vnd.github+json",
               "https://api.github.com" + path]
        if data is not None:
            cmd += ["-H", "Content-Type: application/json"]
            cmd += ["--data-binary", "@" + tmp_path] if tmp_path else ["--data-binary", "@-"]
        out = subprocess.run(cmd, input=None if tmp_path else data, capture_output=True, text=True,
                             encoding="utf-8", errors="replace").stdout
        if not out.strip():
            last = "empty response via " + ip
            continue
        try:
            return json.loads(out)
        except Exception:
            last = out[:200]
    if tmp_path:
        try:
            os.unlink(tmp_path)
        except OSError:
            pass
    sys.exit("API 调用失败 %s %s: %s" % (method, path, last))


# ---------------------------------------------------------------- 1. 本地提交
status = run(["git", "status", "--porcelain"]).stdout.strip()
if status:
    n = len(status.splitlines())
    run(["git", "add", "-A"])
    msg = sys.argv[1] if len(sys.argv) > 1 else \
        "snapshot: " + datetime.datetime.now().strftime("%Y-%m-%d %H:%M")
    r = run(["git", "commit", "-q", "-m", msg])
    if r.returncode != 0:
        print("提交失败：", (r.stdout + r.stderr).strip()[:300])
        sys.exit(1)
    print("本地已提交 %d 项改动" % n)
else:
    print("工作区无改动")

# ---------------------------------------------------------------- 2. 先试 git push
push = run(["git", "push", "-q", "origin", BRANCH])
if push.returncode == 0:
    print("已通过 git push 推送")
    sys.exit(0)
print("git 通道不可用（%s），改用 API" % push.stderr.strip().splitlines()[-1][:60])

# ---------------------------------------------------------------- 3. 读取本地树
local = {}
out = run(["git", "-c", "core.quotepath=false", "ls-tree", "-r", "-z", "HEAD"]).stdout
for chunk in out.split("\0"):
    if not chunk:
        continue
    meta, path = chunk.split("\t", 1)
    mode, typ, sha = meta.split()
    local[path] = (mode, sha)

# ---------------------------------------------------------------- 4. 读取远程树
ref = call("GET", "/repos/%s/git/ref/heads/%s" % (REPO, BRANCH))
if "object" in ref:
    parent = ref["object"]["sha"]
    remote_tree = call("GET", "/repos/%s/git/commits/%s" % (REPO, parent))["tree"]["sha"]
    rtree = call("GET", "/repos/%s/git/trees/%s?recursive=1" % (REPO, remote_tree))
    remote = {x["path"]: x["sha"] for x in rtree.get("tree", []) if x["type"] == "blob"}
else:
    parent = None
    remote_tree = None
    remote = {}

added = [p for p in local if p not in remote]
changed = [p for p in local if p in remote and remote[p] != local[p][1]]
removed = [p for p in remote if p not in local]
print("新增 %d · 修改 %d · 删除 %d" % (len(added), len(changed), len(removed)))

if not (added or changed or removed):
    print("远程已是最新，无需推送")
    sys.exit(0)

# 全量备份场景下变更可能有几千个文件，逐个 blob 会撞 API 限流（5000 次/小时）。
# 超过阈值就让用户等 git 通道恢复，别硬推。
# 只统计需要上传的（新增 + 修改）；删除只是 tree 条目，不产生 blob 请求
if len(added) + len(changed) > 300:
    print("需要上传 %d 个文件，超过 API 推送安全阈值（300），请等 git 通道恢复后重跑"
          % (len(added) + len(changed)))
    sys.exit(2)

entries = []
for p in added + changed:
    mode, _ = local[p]
    with open(os.path.join(ROOT, p), "rb") as fh:
        raw = fh.read()
    blob = call("POST", "/repos/%s/git/blobs" % REPO,
                {"content": base64.b64encode(raw).decode(), "encoding": "base64"})
    if "sha" not in blob:
        sys.exit("上传失败 %s: %s" % (p, json.dumps(blob, ensure_ascii=False)[:200]))
    entries.append({"path": p, "mode": "100755" if mode == "100755" else "100644",
                    "type": "blob", "sha": blob["sha"]})
for p in removed:
    entries.append({"path": p, "mode": "100644", "type": "blob", "sha": None})

tree_payload = {"tree": entries}
if remote_tree:
    tree_payload["base_tree"] = remote_tree
tree = call("POST", "/repos/%s/git/trees" % REPO, tree_payload)

msg = sys.argv[1] if len(sys.argv) > 1 else \
    "snapshot: " + datetime.datetime.now().strftime("%Y-%m-%d %H:%M")
commit = call("POST", "/repos/%s/git/commits" % REPO,
              {"message": msg, "tree": tree["sha"], "parents": [parent] if parent else []})

if parent:
    call("PATCH", "/repos/%s/git/refs/heads/%s" % (REPO, BRANCH), {"sha": commit["sha"]})
else:
    call("POST", "/repos/%s/git/refs" % REPO,
         {"ref": "refs/heads/" + BRANCH, "sha": commit["sha"]})

print("已推送到 %s → %s" % (REPO, commit["sha"][:7]))
print("https://github.com/%s/commits/%s" % (REPO, BRANCH))
