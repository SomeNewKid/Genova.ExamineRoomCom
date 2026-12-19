# Genova.ExamineRoomCom

The [Examine Room](https://www.examineroom.com) website provides personal reviews of classic adventure games, each time providing an actual rating against an expected rating.

> [!WARNING]
> This Genova website is published for source review and experimentation. It is not ready for production use.

> [!IMPORTANT]
> Restoring the solution requires authenticated access to the private Genova NuGet feed. A public clone does not include the credentials needed to restore the Genova packages.

## Installation

Install the .NET 8 SDK and configure access to the Genova NuGet feed. From the repository root, run

```bash
dotnet restore
dotnet build --no-restore
```

## Usage

Start the included host with the HTTPS launch profile to use the local address configured in [appsettings.json](ExamineRoomCom.Host/appsettings.json).

```bash
dotnet run --project ExamineRoomCom.Host --launch-profile https
```

Open [https://localhost:7299](https://localhost:7299) to browse the timeline.

## Notes

The website runs through the Genova engine on the multi-tenant ASP.NET Core platform. You can also reference the `ExamineRoomCom` library from another Genova host.

[games.json](ExamineRoomCom/Data/games.json) supplies the timeline and ratings. Each game's `slug` matches its Markdown filename in [wwwroot](ExamineRoomCom/wwwroot). For example, `zork` maps to [zork.md](ExamineRoomCom/wwwroot/zork.md). Rebuild after editing content or assets because the library embeds both at build time.

## Third-Party Notices

The website directly references `Snappier` (BSD-3-Clause) and `ZstdSharp.Port` (MIT). See each package's NuGet metadata for license terms and the [site notices](ExamineRoomCom/wwwroot/notices.md) for game ownership and rating system credits.

## License

GNU General Public License v3.0. See the [LICENSE](LICENSE) file for details.
