option casemap:none
.code
; Both properties are existential tests over the same equipment counts.
; Combine the flags and skip nonpositive counts before following pointers.
flags proc
    mov rdx,2000400000h
    test [rcx+630h],rdx
    jne found
    mov r9d,[rcx+6ch]
    test r9d,r9d
    jle miss
    mov rax,[rcx+60h]
scan:
    cmp qword ptr [rax+8],0
    jle advance
    mov rcx,[rax]
    test [rcx+410h],rdx
    jne found
advance:
    add rax,10h
    dec r9d
    jne scan
miss:
    xor eax,eax
    jmp short leaveFlags
found:
    mov al,1
leaveFlags:
    ret
flags endp
db 0cch,0cch,0cch,0cch
lookahead proc
    lea rax,[rsi+60h]
    cmp rax,r15
    jae current
    mov rax,[rax]
    prefetcht0 [rax+88h]
current:
    mov rax,[rsi]
    mov eax,[rax+88h]
    ret
lookahead endp
end
