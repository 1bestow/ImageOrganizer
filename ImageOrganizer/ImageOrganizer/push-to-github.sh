#!/bin/bash

# GitHub 仓库推送脚本
# 使用方法: ./push-to-github.sh YOUR_GITHUB_USERNAME

set -e  # 遇到错误立即退出

if [ -z "$1" ]; then
    echo "❌ 请提供 GitHub 用户名"
    echo "用法: ./push-to-github.sh your_username"
    exit 1
fi

USERNAME=$1
REPO_NAME="ImageOrganizer"
REPO_URL="https://github.com/$USERNAME/$REPO_NAME.git"

# 获取脚本所在目录
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

echo "🚀 准备推送代码到 GitHub..."
echo "📂 当前目录: $(pwd)"
echo "📦 仓库地址: $REPO_URL"

# 检查是否是 git 仓库
if [ ! -d ".git" ]; then
    echo "🆕 初始化 Git 仓库..."
    git init
    git config user.email "developer@example.com"
    git config user.name "Developer"
fi

# 检查是否有文件需要提交
if [ -n "$(git status --porcelain)" ]; then
    echo "📝 添加并提交文件..."
    git add .
    git commit -m "Update: Add push script and additional files" || echo "⚠️ 没有新文件需要提交"
else
    echo "✅ 所有文件已提交"
fi

# 检查是否已配置远程仓库
if git remote -v > /dev/null 2>&1; then
    echo "📝 删除现有远程仓库配置..."
    git remote remove origin 2>/dev/null || true
fi

# 添加远程仓库
echo "🔗 添加远程仓库..."
git remote add origin "$REPO_URL"

# 重命名分支
echo "🔄 设置分支名称为 main..."
git branch -M main

# 推送代码
echo "📤 正在推送代码..."
if git push -u origin main; then
    echo ""
    echo "✅ 推送成功！"
    echo ""
    echo "🎉 您的代码已上传到: $REPO_URL"
    echo ""
    echo "📋 接下来您可以:"
    echo "   1. 访问 $REPO_URL 查看代码"
    echo "   2. 添加 README 中的徽章"
    echo "   3. 创建 Release 发布版本"
else
    echo ""
    echo "❌ 推送失败，请检查:"
    echo ""
    echo "   1. 是否已在 GitHub 创建仓库:"
    echo "      https://github.com/new"
    echo ""
    echo "   2. 用户名是否正确: $USERNAME"
    echo ""
    echo "   3. 是否已配置 GitHub 认证:"
    echo "      - 如果使用 HTTPS，需要输入 Personal Access Token"
    echo "      - 创建 Token: https://github.com/settings/tokens"
    echo "      - 勾选 'repo' 权限"
    echo ""
    echo "   4. 手动推送命令:"
    echo "      git remote add origin $REPO_URL"
    echo "      git push -u origin main"
    echo ""
    exit 1
fi
