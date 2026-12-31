option casemap:none
.code
; All per-state work lives in expired or not-yet-constructed local scratch.
; Private to the initiating stack frame. No shared storage across updates.
annexInit proc
    mov r13,[rdi+rbx*8]
    xor r12d,r12d
    mov [rsp+1a8h],r12
    ret
annexInit endp
db 0cch,0cch,0cch,0cch
stateInit proc
    mov qword ptr [rsp+1a8h],0
    movsxd rbx,dword ptr [rdi+24h]
    test rbx,rbx
    ret
stateInit endp
db 0cch,0cch,0cch,0cch
provinceArgs proc
    mov rcx,[rdi+18h]
    movzx r9d,r13b
    xor r8d,r8d
    lea rdx,[rbp+228h]
    mov rcx,[rcx+rsi*8]
    ret
provinceArgs endp
db 0cch,0cch,0cch,0cch
; Keep all non-transfer calls synchronous. The caller of the province update
; must be one of the two exact loops, with an initialized local queue.
remember proc
    db 4ch,08dh,015h,011h,022h,033h,044h
    cmp [rbp+5fh],r10
    je eligible
    db 4ch,08dh,015h,012h,022h,033h,044h
    cmp [rbp+5fh],r10
    jne direct
eligible:
    lea r10,[rbp+207h]
    mov r9,[r10]
    xor eax,eax
search:
    cmp rax,r9
    jae insertItem
    cmp [r10+rax*8+8],rcx
    je done
    inc eax
    jmp search
insertItem:
    cmp eax,16
    jae direct
    mov [r10+rax*8+8],rcx
    inc qword ptr [r10]
done:
    ret
direct:
    db 0e9h,014h,022h,033h,044h
remember endp
db 0cch,0cch,0cch,0cch
; Restore all affected lists in first-seen order before leaving the state.
; Windows x64 unwind record covers the 56-byte frame and the nested call.
flush proc
    sub rsp,38h
    mov [rsp+20h],rcx
    xor eax,eax
again:
    cmp rax,[rsp+1e0h]
    jae finish
    mov rcx,[rsp+rax*8+1e8h]
    inc eax
    mov [rsp+28h],eax
    db 0e8h,015h,022h,033h,044h
    mov eax,[rsp+28h]
    jmp again
finish:
    db 4ch,08dh,015h,016h,022h,033h,044h
    cmp [rsp+38h],r10
    jne leaveState
    mov rcx,[rsp+20h]
    add rsp,38h
    db 0e9h,017h,022h,033h,044h
leaveState:
    add rsp,38h
    ret
flush endp
end
