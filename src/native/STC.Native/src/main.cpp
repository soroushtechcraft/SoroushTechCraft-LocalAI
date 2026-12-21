#include "system_info.hpp"
#include <iostream>
int main() {
 const auto info=stc::native::collect_system_info();
 std::cout<<"STC Native System Inspector\n"
          <<"OS: "<<info.operating_system<<'\n'
          <<"Logical CPU threads: "<<info.hardware_threads<<'\n';
 return 0;
}