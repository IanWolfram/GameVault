# GameVault

An ASP.NET Core MVC website that documents one of my favorite hobbies: **video games**.

Built for the Final Project (Check-in 3) — work in progress.

## Tech
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core + SQL Server LocalDB
- Bootstrap 5 + jQuery (served from `wwwroot/lib`)

## Windows / assignment configuration

`appsettings.json` retains SQL Server LocalDB as the default. With the .NET 8 SDK and LocalDB installed, run:

```sh
dotnet run --launch-profile http
```

The Development profile applies the existing EF Core migration and seed data automatically.

## Mac / Docker presentation

Start Docker Desktop, then run:

```sh
./scripts/run-docker.sh
```

Open http://localhost:5080. The script generates a local password in the ignored `.env` file, starts SQL Server 2022 Developer, waits for it to be ready, and runs the MVC app with a connection-string environment override. The default LocalDB connection string is unchanged. No separate EF CLI installation is needed.

The container uses `linux/amd64` emulation on Apple silicon. Microsoft does not officially support SQL Server under emulation; verify the setup on the presentation machine before recording. See [Microsoft's container guidance](https://learn.microsoft.com/en-us/sql/linux/quickstart-install-connect-docker).

SQL Server listens only on `127.0.0.1:14333`. Data persists in the `gamevault_sqlserver-data` Docker volume. Keep `.env` with the same password when reusing that volume.

Press Ctrl+C to stop the website. To stop the database while preserving its data:

```sh
docker compose down
```
