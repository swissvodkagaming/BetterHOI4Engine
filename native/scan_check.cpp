#include <cstdint>
#include <vector>
#include <random>
#include <iostream>
#include <cstring>
#include <algorithm>
using u64 = uint64_t;
extern "C" int testone(u64*,u64,u64);
extern "C" int testpair(u64*,int,u64,u64);
using namespace std;
int main(){
    mt19937 rng(2026);
    vector<u64> table64(4097);
    for(int i=0;i<50000;i++){
        int n=1+(i<1024?i:rng()%2048);
        auto p=table64.data()+(i%2);
        for(int j=0;j<n*2;j++)p[j]=(u64(rng()%8)<<32)+(rng()%16);
        u64 a=p[rng()%(2*n)],b=p[rng()%(2*n)];
        if(i%3==0){int j=2*(rng()%n);a=p[j];b=p[j+1];}
        if(i%5==0)a^=1ull<<63;
        bool match=false;
        for(int j=0;j<n;j++)if(p[2*j]==a&&p[2*j+1]==b)match=true;
        if(testpair(p,n,a,b)!=int(match))return 2;
        if(testone(p,n,a)!=int(find(p,p+n,a)!=p+n))return 3;
    }
    cout<<"PASS 50000 front lists and ordered pairs against scalar search\n";
}
