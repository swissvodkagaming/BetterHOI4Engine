#include <cstdint>
#include <random>
#include <vector>
#include <iostream>
using namespace std;
using U=uint64_t;
extern "C" unsigned erase(U*,unsigned,U);
int main(){
 mt19937_64 gen(4539);
 for(int i=0;i<100000;i++){
  unsigned n=i<1024?i:gen()%507;
  U item=gen();
  vector<U> v(n+4);
  for(auto &a:v)a=gen()%(1+i%100)?gen():item;
  if(n)v[1+gen()%n]=item;
  auto other=v;
  unsigned count=n;
  for(unsigned j=1;j<=count;)if(v[j]==item){v[j]=v[count];count--;}else j++;
  if(erase(other.data()+1,n,item)!=count||v!=other)return 1;
 }
 cout<<"100000 exact list comparisons passed"<<endl;
}
