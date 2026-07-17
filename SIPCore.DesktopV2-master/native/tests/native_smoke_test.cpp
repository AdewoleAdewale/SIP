#include "sipcore_native.h"
#include <iostream>
int main(){
 std::cout<<"SIPCore.Native "<<sc_version()<<"\n";
 if(sc_initialize("SIPCore.Native smoke test",4)!=0)return 1;
 if(sc_register_account("1001","test","example.invalid","udp",5060,"","Test")!=0)return 2;
 char json[8192]{}; int n=sc_get_state_json(json,sizeof(json)); if(n<0)return 3; std::cout<<json<<"\n";
 if(sc_make_call("1002")!=0)return 4; n=sc_get_state_json(json,sizeof(json)); std::cout<<json<<"\n";
 sc_hangup_call("",0); sc_unregister_account(); sc_shutdown(); return 0;
}
