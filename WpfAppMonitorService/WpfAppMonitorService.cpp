#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <tlhelp32.h>
#include <cstdio>
#include <cwchar>
#include <ctime>

#pragma comment(lib, "advapi32.lib")

namespace
{
    constexpr wchar_t kServiceName[] = L"WpfAppMonitorService";
    constexpr wchar_t kTargetProcessName[] = L"UP01_01_Shoes.exe";
    constexpr wchar_t kLogFileName[] = L"WpfMonitorLog.txt";
    constexpr DWORD kCheckIntervalMs = 5000;

    SERVICE_STATUS g_serviceStatus = {};
    SERVICE_STATUS_HANDLE g_statusHandle = nullptr;
    HANDLE g_serviceStopEvent = nullptr;
    wchar_t g_logFilePath[MAX_PATH] = {};

    // Определяет путь к журналу рядом с исполняемым файлом службы.
    void InitializeLogPath()
    {
        GetModuleFileNameW(nullptr, g_logFilePath, MAX_PATH);
        wchar_t* lastSlash = wcsrchr(g_logFilePath, L'\\');
        if (lastSlash != nullptr)
        {
            *(lastSlash + 1) = L'\0';
        }
        wcscat_s(g_logFilePath, MAX_PATH, kLogFileName);
    }

    // Добавляет сообщение с текущим временем в журнал службы.
    void WriteLog(const wchar_t* message, DWORD processId = 0)
    {
        FILE* file = nullptr;
        if (_wfopen_s(&file, g_logFilePath, L"a, ccs=UTF-8") != 0 || file == nullptr)
        {
            return;
        }

        const time_t rawTime = time(nullptr);
        tm timeInfo = {};
        wchar_t timeBuffer[32] = {};
        if (localtime_s(&timeInfo, &rawTime) == 0)
        {
            wcsftime(timeBuffer, 32, L"%Y-%m-%d %H:%M:%S", &timeInfo);
        }

        if (processId > 0)
        {
            fwprintf(file, L"[%s] %s PID: %lu\n", timeBuffer, message, processId);
        }
        else
        {
            fwprintf(file, L"[%s] %s\n", timeBuffer, message);
        }
        fclose(file);
    }

    // Возвращает идентификатор процесса приложения или ноль, если оно не запущено.
    DWORD FindProcessId(const wchar_t* processName)
    {
        DWORD processId = 0;
        const HANDLE snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
        if (snapshot == INVALID_HANDLE_VALUE)
        {
            return 0;
        }

        PROCESSENTRY32W entry = {};
        entry.dwSize = sizeof(entry);
        if (Process32FirstW(snapshot, &entry))
        {
            do
            {
                if (_wcsicmp(entry.szExeFile, processName) == 0)
                {
                    processId = entry.th32ProcessID;
                    break;
                }
            } while (Process32NextW(snapshot, &entry));
        }

        CloseHandle(snapshot);
        return processId;
    }

    void ReportStatus(DWORD currentState, DWORD win32ExitCode = NO_ERROR, DWORD waitHint = 0)
    {
        g_serviceStatus.dwCurrentState = currentState;
        g_serviceStatus.dwWin32ExitCode = win32ExitCode;
        g_serviceStatus.dwWaitHint = waitHint;
        g_serviceStatus.dwCheckPoint = 0;
        SetServiceStatus(g_statusHandle, &g_serviceStatus);
    }

    // Обрабатывает команды остановки службы.
    void WINAPI ServiceControlHandler(DWORD controlCode)
    {
        if ((controlCode == SERVICE_CONTROL_STOP || controlCode == SERVICE_CONTROL_SHUTDOWN) &&
            g_serviceStatus.dwCurrentState == SERVICE_RUNNING)
        {
            g_serviceStatus.dwControlsAccepted = 0;
            ReportStatus(SERVICE_STOP_PENDING, NO_ERROR, 10000);
            SetEvent(g_serviceStopEvent);
        }
    }

    // Проверяет процесс приложения и записывает только изменения его состояния.
    DWORD WINAPI ServiceWorkerThread(LPVOID parameter)
    {
        UNREFERENCED_PARAMETER(parameter);
        WriteLog(L"Служба мониторинга запущена.");

        bool firstCheck = true;
        bool wasRunning = false;
        DWORD lastProcessId = 0;

        while (WaitForSingleObject(g_serviceStopEvent, kCheckIntervalMs) == WAIT_TIMEOUT)
        {
            const DWORD currentProcessId = FindProcessId(kTargetProcessName);
            const bool isRunning = currentProcessId != 0;

            if (isRunning && !wasRunning)
            {
                WriteLog(L"Приложение запущено.", currentProcessId);
            }
            else if (isRunning && currentProcessId != lastProcessId)
            {
                WriteLog(L"Приложение перезапущено.", currentProcessId);
            }
            else if (!isRunning && firstCheck)
            {
                WriteLog(L"Приложение не запущено.");
            }
            else if (!isRunning && wasRunning)
            {
                WriteLog(L"Приложение остановлено.");
            }

            wasRunning = isRunning;
            lastProcessId = currentProcessId;
            firstCheck = false;
        }

        WriteLog(L"Служба мониторинга остановлена.");
        return ERROR_SUCCESS;
    }

    // Точка входа службы Windows.
    void WINAPI ServiceMain(DWORD argc, LPWSTR* argv)
    {
        UNREFERENCED_PARAMETER(argc);
        UNREFERENCED_PARAMETER(argv);
        InitializeLogPath();

        g_statusHandle = RegisterServiceCtrlHandlerW(kServiceName, ServiceControlHandler);
        if (g_statusHandle == nullptr)
        {
            return;
        }

        g_serviceStatus.dwServiceType = SERVICE_WIN32_OWN_PROCESS;
        ReportStatus(SERVICE_START_PENDING, NO_ERROR, 5000);

        g_serviceStopEvent = CreateEventW(nullptr, TRUE, FALSE, nullptr);
        if (g_serviceStopEvent == nullptr)
        {
            ReportStatus(SERVICE_STOPPED, GetLastError());
            return;
        }

        g_serviceStatus.dwControlsAccepted = SERVICE_ACCEPT_STOP | SERVICE_ACCEPT_SHUTDOWN;
        ReportStatus(SERVICE_RUNNING);

        const HANDLE workerThread = CreateThread(nullptr, 0, ServiceWorkerThread, nullptr, 0, nullptr);
        if (workerThread != nullptr)
        {
            WaitForSingleObject(workerThread, INFINITE);
            CloseHandle(workerThread);
            ReportStatus(SERVICE_STOPPED);
        }
        else
        {
            ReportStatus(SERVICE_STOPPED, GetLastError());
        }

        CloseHandle(g_serviceStopEvent);
        g_serviceStopEvent = nullptr;
    }
}

int wmain()
{
    SERVICE_TABLE_ENTRYW serviceTable[] = {
        { const_cast<LPWSTR>(kServiceName), ServiceMain },
        { nullptr, nullptr }
    };

    if (!StartServiceCtrlDispatcherW(serviceTable))
    {
        const DWORD error = GetLastError();
        if (error == ERROR_FAILED_SERVICE_CONTROLLER_CONNECT)
        {
            fwprintf(stderr, L"Запустите программу как службу Windows. Инструкция находится в README.txt.\n");
        }
        return static_cast<int>(error);
    }

    return 0;
}
