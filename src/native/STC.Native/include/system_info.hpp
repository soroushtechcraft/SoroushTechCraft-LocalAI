#pragma once
#include <cstdint>
#include <string>
namespace stc::native {
struct SystemInfo {
    std::string operating_system;
    unsigned int hardware_threads;
    std::uint64_t total_memory_bytes;
    std::uint64_t available_memory_bytes;
};
SystemInfo collect_system_info();
}