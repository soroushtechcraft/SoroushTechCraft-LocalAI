#include "system_info.hpp"
#include <iomanip>
#include <iostream>

namespace {
double to_gib(std::uint64_t bytes) {
    return static_cast<double>(bytes) / (1024.0 * 1024.0 * 1024.0);
}
}

int main() {
    const auto info = stc::native::collect_system_info();
    std::cout << "STC Native System Inspector\n"
              << "OS: " << info.operating_system << '\n'
              << "Logical CPU threads: " << info.hardware_threads << '\n'
              << std::fixed << std::setprecision(2)
              << "Physical memory (GiB): " << to_gib(info.total_memory_bytes) << '\n'
              << "Available memory (GiB): " << to_gib(info.available_memory_bytes) << '\n';
    return 0;
}