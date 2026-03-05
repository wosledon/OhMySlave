# OhMySlave - React 前端部署指南

## 快速开始

### 1. 安装 Node.js

确保已安装 Node.js 18+ 和 npm。

下载地址：https://nodejs.org/

### 2. 安装依赖

```bash
cd src/OhMySlave.Web
npm install
```

### 3. 配置环境变量

复制 `.env.example` 为 `.env`：

```bash
cp .env.example .env
```

修改 API 地址（如果需要）：

```env
VITE_API_BASE_URL=http://localhost:5000/api
```

### 4. 启动开发服务器

```bash
# 终端 1 - 启动 API
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj

# 终端 2 - 启动 React 前端
cd src/OhMySlave.Web
npm run dev
```

访问 http://localhost:5001

---

## 生产部署

### 1. 构建前端

```bash
cd src/OhMySlave.Web
npm run build
```

构建输出到 `wwwroot` 目录。

### 2. 运行 .NET 后端

```bash
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj
```

前端静态文件将由 .NET 后端提供。

---

## 使用 .NET Aspire

### 启动 Aspire AppHost

```bash
dotnet run --project src/OhMySlave.AppHost/OhMySlave.AppHost.csproj
```

Aspire 会自动启动 API 和前端项目。

---

## 故障排查

### 问题：前端无法连接 API

**解决方案**:
1. 确保 API 项目正在运行
2. 检查 `.env` 文件中的 `VITE_API_BASE_URL` 配置
3. 检查浏览器控制台是否有 CORS 错误

### 问题：构建失败

**解决方案**:
```bash
# 清理并重新安装
rm -rf node_modules package-lock.json
npm install
npm run build
```

---

## 技术栈

- React 18
- Vite 5
- Material-UI (MUI) v5
- TypeScript 5
- React Router 6
- Axios

---

**更新时间**: 2024 年
**版本**: v1.0.0
