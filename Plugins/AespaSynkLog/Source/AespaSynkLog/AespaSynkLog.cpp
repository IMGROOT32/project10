#include "AespaSynkLog.h"
#include "Modules/ModuleManager.h"
#include "Logging/LogMacros.h"

IMPLEMENT_MODULE(FAespaSynkLog, AespaSynkLog)

void FAespaSynkLog::StartupModule()
{
    UE_LOG(LogTemp, Warning, TEXT("AespaSynkLog Module Started"));
}

void FAespaSynkLog::ShutdownModule()
{
    UE_LOG(LogTemp, Warning, TEXT("AespaSynkLog Module Shutdown"));
}