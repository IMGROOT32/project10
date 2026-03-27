#pragma once

#include "Modules/ModuleManager.h"

class FAespaSynkLog : public IModuleInterface
{
public:
    virtual void StartupModule() override;
    virtual void ShutdownModule() override;
};