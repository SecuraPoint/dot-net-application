{ pkgs ? import <nixpkgs> {} }:

pkgs.mkShell {
  packages = [
    pkgs.dotnet-sdk_8
    pkgs.trivy
    pkgs.jq
    pkgs.git
  ];

  DOTNET_CLI_TELEMETRY_OPTOUT = "1";
  DOTNET_NOLOGO = "1";

  shellHook = ''
    echo "MachineStats Trivy demo shell"
    echo "Run: dotnet restore --use-lock-file"
    echo "Run: dotnet test"
    echo "Run: ASPNETCORE_URLS=http://localhost:5080 dotnet run --project src/MachineStats.Web"
  '';
}
