#pragma once

#ifdef LIBAPI_EXPORT
#define LIBAPI __declspec(dllexport)
#else
#define LIBAPI __declspec(dllimport)
#endif

#ifdef __cplusplus
extern "C" {
#endif

// Prompts user to select their iwad folder on first install, then returns that value afterwards 
LIBAPI const char* uwp_GetIWADDir(void);

// Returns cmd line wad config to pass into the application
LIBAPI const char* uwp_RunLauncher(void);

#ifdef __cplusplus
}
#endif
