#include "system_info.hpp"
#include <thread>

#if defined(_WIN32)
#include <windows.h>
#define STC_OS "Windows"
#elif defined(__APPLE__)
#include <sys/types.h>
#include <sys/sysctl.h>
#define STC_OS "macOS"
#elif defined(__linux__)
#include <sys/sysinfo.h>
#define STC_OS "Linux"
#else
#define STC_OS "Unknown"
#endif

namespace stc::native {
SystemInfo collect_system_info() {
    const auto count = std::thread::hardware_concurrency();
    std::uint64_t total = 0;
    std::uint64_t available = 0;

#if defined(_WIN32)
    MEMORYSTATUSEX memory{};
    memory.dwLength = sizeof(memory);
    if (GlobalMemoryStatusEx(&memory)) {
        total = memory.ullTotalPhys;
        available = memory.ullAvailPhys;
    }
#elif defined(__linux__)
    struct sysinfo memory{};
    if (sysinfo(&memory) == 0) {
        total = static_cast<std::uint64_t>(memory.totalram) * memory.mem_unit;
        available = static_cast<std::uint64_t>(memory.freeram) * memory.mem_unit;
    }
#elif defined(__APPLE__)
    std::uint64_t memory = 0;
    std::size_t length = sizeof(memory);
    int mib[2] = {CTL_HW, HW_MEMSIZE};
    if (sysctl(mib, 2, &memory, &length, nullptr, 0) == 0) {
        total = memory;
    }
#endif

    return {STC_OS, count == 0 ? 1U : count, total, available};
}
}