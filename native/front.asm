option casemap:none
.code
; Membership only. The caller never needs an index.
; R14 = table, RBP = count, RBX = pointer to find.
contains proc
    xor eax,eax
    cmp rbp,8
    jb tailone
    vmovq xmm0,rbx
    vpbroadcastq ymm0,xmm0
    lea rcx,[rbp-8]
eight:
    vpcmpeqq ymm1,ymm0,[r14+rax*8]
    vpcmpeqq ymm2,ymm0,[r14+rax*8+32]
    vpor ymm1,ymm1,ymm2
    vptest ymm1,ymm1
    jnz hitone
    add rax,8
    cmp rax,rcx
    jbe eight
    vzeroupper
    cmp rax,rbp
    je missed
tailone:
    cmp [r14+rax*8],rbx
    je found
    inc rax
    cmp rax,rbp
    jb tailone
missed:
    xor eax,eax
    ret
hitone:
    vzeroupper
found:
    mov eax,1
    ret
contains endp
db 0cch,0cch,0cch,0cch
; RAX = table, ECX = count, RBP:RBX = ordered pair.
; Compare adjacent 64-bit lanes together. Never match across pair boundaries.
containsPair proc
    cmp ecx,4
    jb tailtwo
    vmovq xmm0,rbp
    vpinsrq xmm0,xmm0,rbx,1
    vinserti128 ymm0,ymm0,xmm0,1
four:
    vpcmpeqq ymm1,ymm0,[rax]
    vpcmpeqq ymm2,ymm0,[rax+32]
    vpermilpd ymm3,ymm1,5
    vpermilpd ymm4,ymm2,5
    vpand ymm1,ymm1,ymm3
    vpand ymm2,ymm2,ymm4
    vpor ymm1,ymm1,ymm2
    vptest ymm1,ymm1
    jnz hittwo
    add rax,64
    sub ecx,4
    cmp ecx,4
    jae four
    vzeroupper
    test ecx,ecx
    jz notpair
tailtwo:
    cmp [rax],rbp
    jne nextpair
    cmp [rax+8],rbx
    je matched
nextpair:
    add rax,16
    dec ecx
    jnz tailtwo
notpair:
    xor eax,eax
    ret
hittwo:
    vzeroupper
matched:
    mov eax,1
    ret
containsPair endp
ifdef SELFTEST
testone proc
    push rbp
    push rbx
    push r14
    sub rsp,32
    mov r14,rcx
    mov rbp,rdx
    mov rbx,r8
    call contains
    add rsp,32
    pop r14
    pop rbx
    pop rbp
    ret
testone endp
testpair proc
    push rbp
    push rbx
    sub rsp,40
    mov rax,rcx
    mov ecx,edx
    mov rbp,r8
    mov rbx,r9
    call containsPair
    add rsp,40
    pop rbx
    pop rbp
    ret
testpair endp
endif
end
