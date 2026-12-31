option casemap:none
.code
; Compare path candidates using the existing priority order and tie breaks.
; The 16-bit value includes both flag bytes. Only three bits affect order.
earlier proc
    movzx r8d,word ptr [rcx+1dh]
    movzx r9d,word ptr [rdx+1dh]
    mov eax,r8d
    xor eax,r9d
    test eax,100h
    jne primary
    mov rax,[rcx]
    cmp rax,[rdx]
    jne cost
    and r8d,0a0h
    and r9d,0a0h
    xor r8d,20h
    xor r9d,20h
    cmp r8d,r9d
    jne below
    mov rax,[rcx+8]
    cmp rax,[rdx+8]
    jne distance
    mov al,[rcx+1ch]
    cmp al,[rdx+1ch]
    jne below
    mov ax,[rcx+18h]
    cmp ax,[rdx+18h]
below:
    setb al
    ret
primary:
    shr r9d,8
    mov eax,r9d
    and eax,1
    ret
cost:
    setg al
    ret
distance:
    setl al
    ret
earlier endp
end
