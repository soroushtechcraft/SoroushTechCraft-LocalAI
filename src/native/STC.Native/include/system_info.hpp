#pragma once
#include <string>
namespace stc::native {
struct SystemInfo { std::string operating_system; unsigned int hardware_threads; };
SystemInfo collect_system_info();
}