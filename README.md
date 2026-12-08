# Dotnet-DDD

## 指令

```bash
# 安裝EF cli
dotnet tool install -g dotnet-ef

# 建立資料庫schema
dotnet ef database update --project WebApi.csproj

# 啟動專案
dotnet watch run --project WebApi.csproj

# 執行單元測試與 MSSQL 整合測試（需要 Docker）
dotnet test Tests/ApplicationLayer.Test/ApplicationLayer.Test.csproj
```

整合測試會透過 `Testcontainers.MsSql` 自動啟動 MSSQL Server 容器，
測試完成後自動清理容器。

正式環境請透過環境變數設定 JWT：

```bash
export Jwt__Key="replace-with-a-long-random-secret"
```
