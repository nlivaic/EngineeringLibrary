# Usage: migrations_su.ps1 <previous_migration> <next_migration_number> <next_migration_name>
# Usage: migrations_su.ps1 '0001_Initial' '0003_StudycastIntegration'
$previous_migration=$args[0]
$next_migration_name=$args[1]
$full_script_path="../EngineeringLibrary.Migrations/EngineeringLibraryScripts/" + $next_migration_name + ".sql"
cd ./src/EngineeringLibrary.Data
dotnet ef migrations add $next_migration_name --startup-project ../EngineeringLibrary.Api/EngineeringLibrary.Api.csproj --context EngineeringLibraryDbContext
if ($previous_migration -eq '')
{
    dotnet ef migrations script --startup-project ../EngineeringLibrary.Api/EngineeringLibrary.Api.csproj --context EngineeringLibraryDbContext -o $full_script_path
}
else
{
    dotnet ef migrations script --startup-project ../EngineeringLibrary.Api/EngineeringLibrary.Api.csproj --context EngineeringLibraryDbContext $previous_migration $next_migration_name -o $full_script_path
}
cd ../..