#include <cstdint>
#include <cstdio>
#include <random>
#include <cstddef>

struct Node {
    int64_t cost, distance, unused;
    uint16_t id, pad;
    uint8_t terrain, flags, primary, spare;
};
struct Item { uint8_t pad[0x410]; uint64_t bits; };
struct Entry { Item* item; int64_t count; };
struct Unit {
    uint8_t pad[0x60];
    Entry* entries;
    int32_t reserved, count;
    uint8_t unused[0x630-0x70];
    uint64_t bits;
};
static_assert(offsetof(Unit,bits)==0x630 && offsetof(Node,primary)==0x1e);
extern "C" bool earlier(const Node*,const Node*);
extern "C" bool flags(const Unit*);

static bool reference(const Node &a,const Node &b) {
    if ((a.primary ^ b.primary) & 1) return (a.primary&1)==0;
    if (a.cost!=b.cost) return a.cost>b.cost;
    if ((a.flags ^ b.flags) & 128) return (a.flags&128)==0;
    if ((a.flags ^ b.flags) & 32) return (a.flags&32)!=0;
    if (a.distance!=b.distance) return a.distance<b.distance;
    if (a.terrain!=b.terrain) return a.terrain<b.terrain;
    return a.id<b.id;
}
static bool has(const Unit &u,uint64_t bit) {
    if (u.bits&bit) return true;
    for(int i=0;i<u.count;i++)
        if ((u.entries[i].item->bits&bit) && u.entries[i].count>0) return true;
    return false;
}
int main() {
    std::mt19937_64 rng(414);
    auto node=[&](){ return Node{int64_t(rng()),int64_t(rng()),0,uint16_t(rng()),0,
        uint8_t(rng()),uint8_t(rng()),uint8_t(rng()),0}; };
    Item items[32]={};
    Entry entries[32]={};
    Unit u={};
    u.entries=entries;
    constexpr uint64_t first=1ULL<<22, second=1ULL<<37;
    for(int k=0;k<250000;k++){
        Node a=node(),b=node();
        if(k%8>=1)b.primary=a.primary;
        if(k%8>=2)b.cost=a.cost;
        if(k%8>=3)b.flags=(b.flags&127)|(a.flags&128);
        if(k%8>=4)b.flags=a.flags;
        if(k%8>=5)b.distance=a.distance;
        if(k%8>=6)b.terrain=a.terrain;
        if(k%8>=7)b.id=a.id;
        if(earlier(&a,&b)!=reference(a,b))return 1;
        u.count=int(rng()%34)-1;
        u.bits=rng() & (k%5?~(first|second):~0ULL);
        for(int i=0;i<u.count;i++){
            items[i].bits=rng() & (k%3?~0ULL:~(first|second));
            entries[i]={&items[i],int64_t(rng()%5)-2};
        }
        if(flags(&u)!=(has(u,first)||has(u,second)))return 2;
    }
    puts("PASS 250000 path comparisons and 250000 equipment queries");
}
