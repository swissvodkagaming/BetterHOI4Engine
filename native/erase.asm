; On entry RCX = pointers, EDX = count, R8 = value to remove.
; Return EAX = updated count. Preserve RCX for the caller's index repair.
; Every hit uses the same last-element swap including duplicate values.
option casemap:none
.code
public erase
erase proc
    xor eax,eax
    vmovq xmm0,r8
    vpbroadcastq ymm0,xmm0
blocks:
    lea r9d,[rax+16]
    cmp r9d,edx
    ja tail
    vpcmpeqq ymm1,ymm0,[rcx+rax*8]
    vpcmpeqq ymm2,ymm0,[rcx+rax*8+32]
    vpcmpeqq ymm3,ymm0,[rcx+rax*8+64]
    vpcmpeqq ymm4,ymm0,[rcx+rax*8+96]
    vpor ymm1,ymm1,ymm2
    vpor ymm3,ymm3,ymm4
    vpor ymm1,ymm1,ymm3
    vptest ymm1,ymm1
    jnz hit
    mov eax,r9d
    jmp blocks
hit:
    vpmovmskb r10d,ymm1
    bsf r10d,r10d
    shr r10d,3
    add eax,r10d
    ; The first group with a hit can be later than the earliest matching lane.
    ; No earlier lane in any group can match, so continue in scalar order.
tail:
    cmp eax,edx
    jae done
    cmp [rcx+rax*8],r8
    je removeone
    inc eax
    jmp blocks
removeone:
    dec edx
    mov r10,[rcx+rdx*8]
    mov [rcx+rax*8],r10
    jmp blocks
done:
    mov eax,edx
    vzeroupper
    ret
erase endp
end
