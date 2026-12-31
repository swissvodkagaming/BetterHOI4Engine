option casemap:none
.code
; Only collect a single transfer/controller effect over an owned-state list.
; Mixed actions and other scope kinds must see the standard immediate results.
startGroup proc
    mov byte ptr [rsp+30h],0
    db 4ch,08dh,015h,021h,022h,033h,044h
    cmp [rdi],r10
    jne outside
    cmp dword ptr [rdi+14h],1
    jne outside
    mov rax,[rdi+8]
    mov rax,[rax]
    db 4ch,08dh,015h,022h,022h,033h,044h
    cmp [rax],r10
    je accept
    db 4ch,08dh,015h,023h,022h,033h,044h
    cmp [rax],r10
    jne outside
    cmp dword ptr [rax+14h],1
    jne outside
    mov rax,[rax+8]
    mov rax,[rax]
    db 4ch,08dh,015h,024h,022h,033h,044h
    cmp [rax],r10
    je accept
    db 4ch,08dh,015h,025h,022h,033h,044h
    cmp [rax],r10
    jne outside
accept:
    mov byte ptr [rsp+30h],1
    db 0e9h,026h,022h,033h,044h
outside:
    ret
startGroup endp
db 0cch
endGroup proc
    cmp byte ptr [rsp+30h],0
    je skip
    db 0e9h,027h,022h,033h,044h
skip:
    ret
endGroup endp
db 0cch
destroyScope proc
    lea rcx,[rsp+38h]
    db 0e9h,028h,022h,033h,044h
destroyScope endp
end
