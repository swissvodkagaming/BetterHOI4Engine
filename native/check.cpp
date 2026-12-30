#include <iostream>
#include <string>
#include <vector>
#include <random>
#include <chrono>
#include <algorithm>
#include <climits>
#include <cstdlib>
using namespace std;
struct List {const string* p; int unused; int n;};
extern "C" int available(const List*,const string*,int);
static_assert(sizeof(string)==32);
int run(const vector<string>& v,const string& stem,int first){
 List x={v.data(),0,(int)v.size()};
 return available(&x,&stem,first);
}
int slow(const vector<string>& v,const string& stem,int n){
 while(find(v.begin(),v.end(),stem+" "+to_string(n))!=v.end()) ++n;
 return n;
}
int main(){
 mt19937 rng(98);
 vector<string> stems={"","Navire de Ligne","A","Two  ",string(72,'t'),string("a\0b",3),"\xc3\xa9"};
 for(int i=0;i<5000;i++){
  string stem=stems[rng()%stems.size()];
  int first=1+rng()%20000;
  vector<string> v;
  for(int j=0;j<120;j++)if(rng()%43)v.push_back(stem+" "+to_string(first+j));
  for(auto t: {"0"," 1","01","1234 ","+1","-1","123x","9999999999","4294967297","", "111111111111"})v.push_back(stem+" "+t);
  v.push_back(v.front());v.push_back(stem);
  shuffle(v.begin(),v.end(),rng);
  if(run(v,stem,first)!=slow(v,stem,first)){cout<<"bad "<<i<<" "<<stem.size()<<" "<<first<<" got "<<run(v,stem,first)<<" expected "<<slow(v,stem,first)<<endl;return 2;}
 }
 string s=stems[1]; vector<string> v;
 for(int i=1;i<=1000000;i++){
  v.push_back(s+" "+to_string(i));
  if(i==15||i==16||i==63||i==64||i==65||i==8665||i==24575||i==24576||i==24577||i==49152||i==1000000){
   auto t=chrono::steady_clock::now(); int n=run(v,s,1);
   auto mid=chrono::steady_clock::now();
   if(n!=(i<16?1:i+1))return 3; // Small lists go straight to the original scan.
   if(i==8665){
    if(slow(v,s,1)!=n)return 4;
    cout<<"8665 baseline us "<<chrono::duration_cast<chrono::microseconds>(chrono::steady_clock::now()-mid).count()<<endl;
   }
   cout<<i<<" indexed us "<<chrono::duration_cast<chrono::microseconds>(mid-t).count()<<endl;
  }
 }
 v[24584]=s+" 024585";
 if(run(v,s,1)!=24585||run(v,s,24577)!=24585||run(v,s,INT_MAX)!=INT_MAX)return 5;
 cout<<"PASS"<<endl;
}
