# OhMySlave - React 前端快速启动

## ✅ 项目已改造完成！

### 技术栈
- **React 18** + **Vite 5**
- **Material-UI (MUI) v5** - Material Design 3
- **TypeScript 5**
- **.NET Aspire 9**

---

## 🚀 快速启动

### 方式一：使用 .NET Aspire（推荐）

```bash
# 1. 安装前端依赖（首次运行）
cd src/OhMySlave.Web
npm install

# 2. 启动整个应用（包括 API 和前端）
dotnet run --project src/OhMySlave.AppHost/OhMySlave.AppHost.csproj
```

**访问地址**:
- API: http://localhost:5000
- React 前端：http://localhost:5001
- Aspire Dashboard: http://localhost:18888

---

### 方式二：分别启动

```bash
# 终端 1 - 启动 API
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj

# 终端 2 - 启动 React 前端
cd src/OhMySlave.Web
npm run dev
```

---

## 📁 项目结构

```
src/OhMySlave.Web/
├── src/
│   ├── components/
│   │   └── Layout.tsx       # 主布局
│   ├── pages/               # 页面组件
│   ├── services/            # API 服务
│   ├── types/               # TypeScript 类型
│   └── App.tsx              # 根组件
├── package.json
├── vite.config.ts
├── tsconfig.json
└── README.md
```

---

## 📖 文档

- `README.md` - 详细项目说明
- `DEPLOYMENT.md` - 部署指南
- `REACT_MIGRATION_COMPLETE.md` - 改造总结

---

## ⚠️ 注意事项

1. **首次运行需要安装依赖**: `npm install`
2. **开发环境**: API 项目必须先启动
3. **Node.js 版本**: 需要 18+

---

**完成时间**: 2024 年
**状态**: ✅ 可以使用
