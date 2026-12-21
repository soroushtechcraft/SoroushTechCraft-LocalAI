#include "system_info.hpp"
#include <thread>
#if defined(_WIN32)
#define STC_OS "Windows"
#elif defined(__APPLE__)
#define STC_OS "macOS"
#elif defined(__linux__)
#define STC_OS "Linux"
#else
#define STC_OS "Unknown"
#endif
namespace stc::native {
SystemInfo collect_system_info() {
 const auto count=std::thread::hardware_concurrency();
 return {STC_OS,count==0?1U:count};
}
}