option casemap:none
.code
; The native annexation iterates a snapshot of the losing country's states.
; Keep the country queue in its caller's frame for that loop only.
beginState proc
    mov r13,[rdi+rbx*8]
    xor r12d,r12d
    test rbx,rbx
    jne keep
    mov [rsp+1a8h],r12
keep:
    ret
beginState endp
db 0cch,0cch,0cch,0cch
endState proc
    lea eax,[rbx+1]
    cmp eax,[rbp-54h]
    jge complete
    db 0e9h,011h,022h,033h,044h
complete:
    db 0e9h,012h,022h,033h,044h
endState endp
end
