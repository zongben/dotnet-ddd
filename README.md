# Dotnet-DDD

## 指令

```bash
# 安裝EF cli
dotnet tool install -g dotnet-ef

# 建立資料庫schema
dotnet ef database update --project WebApi.csproj

# 啟動專案
dotnet watch run --project WebApi.csproj
```

正式環境請透過環境變數設定 JWT：

```bash
export Jwt__Key="replace-with-a-long-random-secret"
```
