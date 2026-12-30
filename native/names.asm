; Windows x64, exact-match suffix search. The original generator verifies
; the chosen name and retains all formatting and allocation responsibilities.
; RCX = list (ptr, reserved, int count), RDX = stem string, R8D = first.
; No persistent state, no pointer escapes, runs independently on each thread.
OPTION CASEMAP:NONE
.code
public available
available PROC FRAME
    push rsi
    .pushreg rsi
    push rdi
    .pushreg rdi
    push r12
    .pushreg r12
    sub rsp,3072
    .allocstack 3072
    .endprolog
    mov r8d,r8d
    mov eax,r8d
    test eax,eax
    jle done
    movsxd r12,dword ptr [rcx+12]
    cmp r12,16
    jl done
    add r12,rax
    cmp r12,7fffffffh
    ja done
    sub r12,rax
    shl r12,5
    mov r9,[rcx]
    add r12,r9
    mov [rsp+3104],r9
    mov r11,[rdx+16]
    mov r10,rdx
    cmp qword ptr [rdx+24],15
    jbe clearbits
    mov r10,[rdx]
clearbits:
    mov rdi,rsp
    xor eax,eax
    mov ecx,384
    rep stosq
    mov r9,[rsp+3104]
nextname:
    mov rdx,[r9+16]
    sub rdx,r11
    sub rdx,2
    cmp rdx,9
    ja advance
    mov rdi,r9
    cmp qword ptr [r9+24],15
    jbe inlinebuf
    mov rdi,[r9]
inlinebuf:
    cmp byte ptr [rdi+r11],32
    jne advance
    cmp byte ptr [rdi+r11+1],48
    je advance
    mov rsi,r10
    mov rcx,r11
    test rcx,rcx
    repe cmpsb
    jne advance
    xor eax,eax
digits:
    movzx ecx,byte ptr [rdi+1]
    sub ecx,48
    cmp ecx,9
    ja advance
    imul rax,rax,10
    add rax,rcx
    inc rdi
    dec rdx
    jns digits
    sub rax,r8
    cmp rax,24576
    jae advance
    bts qword ptr [rsp],rax
advance:
    add r9,32
    cmp r9,r12
    jb nextname
    xor ecx,ecx
scan:
    mov rax,[rsp+rcx*8]
    not rax
    test rax,rax
    jnz found
    inc ecx
    cmp ecx,384
    jb scan
    add r8d,24576
    jmp clearbits
found:
    bsf rax,rax
    shl ecx,6
    add eax,ecx
    add eax,r8d
done:
    add rsp,3072
    pop r12
    pop rdi
    pop rsi
    ret
available ENDP
END
