option casemap:none
.code
; The two state loops already have a local border queue and mandatory flush.
; Continue to register every province, affected owner and dirty area.
; Drain the native dirty list with the border queue, except for full rebuilds.
gate proc
    db 4ch,08dh,015h,011h,022h,033h,044h
    cmp [rbp+5fh],r10
    je batched
    db 4ch,08dh,015h,012h,022h,033h,044h
    cmp [rbp+5fh],r10
    jne direct
batched:
    cmp qword ptr [rbp+207h],0
    je direct
    db 080h,03dh,013h,022h,033h,044h,0
    jne direct
    ret
direct:
    db 0e9h,014h,022h,033h,044h
gate endp
db 0cch,0cch,0cch,0cch
drain proc
    mov [rsp+28h],rcx
    cmp qword ptr [rsp+1e8h],0
    je done
    db 0e9h,015h,022h,033h,044h
done:
    ret
drain endp
end
