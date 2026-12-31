"""Compare the assembled templates with the new routines in Data.cs."""
from pathlib import Path
import re
import struct

native = Path(__file__).resolve().parent
patch = (native.parent / "Data.cs").read_text(encoding="utf8")
start = 0x40B5286
offset = 56600576 + start - 0x40B5000
actual = bytearray(0x40b5495 - start)
edits = {}
for pos, data in re.findall(r'Set\(data, (\d+), "([0-9a-f]+)"\)', patch):
    index = int(pos) - offset
    edits.update((int(pos)+i, b) for i,b in enumerate(bytes.fromhex(data)))
    if 0 <= index < len(actual):
        raw = bytes.fromhex(data)
        actual[index:index + len(raw)] = raw

def assemble(name, address, symbols):
    obj = (native / (name + ".obj")).read_bytes()
    section, _, _, size, ptr, _, _, reloc = struct.unpack_from("<8sIIIIIIH", obj, 20)
    if section != b".text$mn" or reloc:
        raise ValueError("Unexpected object format")
    buf = bytearray(obj[ptr:ptr + size])
    for key, rva in symbols.items():
        token = bytes([key, 0x22, 0x33, 0x44])
        if buf.count(token) != 1:
            raise ValueError("Unexpected symbol count")
        site = buf.index(token)
        struct.pack_into("<i", buf, site, rva - (address + site + 4))
    return buf

fold = assemble("fold", start, {
    0x11: 0x71df71, 0x12: 0xa2c47c,  # Two province loop return sites
    0x14: 0x754680, 0x15: 0x754680,  # Immediate and delayed refresh
    0x16: 0x71df97, 0x17: 0xa2dbd0,  # Annexation continuation and state update
})
scope = assemble("scope", 0x40b5374, {
    0x21: 0x27f7068, 0x22: 0x27d8e48, 0x23: 0x2a3e838,
    0x24: 0x27f24e8, 0x25: 0x27f26f0,  # Scope and effect types
    0x26: 0xf71b00, 0x27: 0xf771b0, 0x28: 0x57dc90,
})
expected = fold + bytes(-(start + len(fold)) % 4) + bytes.fromhex("01 04 01 00 04 62 00 00") + scope
regions = assemble("regions", 0x40b5400, {
    0x11: 0x71df71, 0x12: 0xa2c47c, 0x13: 0x33fb2b8 - 1,  # Trailing compare immediate
    0x14: 0xd5ec90, 0x15: 0xd5ec90,
})
site = 0x40b531e
drain = 0x40b5400 + regions.index(b"\xcc" * 4) + 4
expected[site-start:site-start+5] = b"\xe8" + struct.pack("<i", drain - (site + 5))
flags, ahead = assemble("ships", 0, {}).split(b"\xcc" * 4)
span = assemble("span", 0x40b546a, {0x11: 0xa2dbd0, 0x12: 0x40b531a})
expected = expected.ljust(0x40b5400 - start, b"\0") + regions + ahead + span
if expected != actual:
    raise ValueError("Transfer code differs from the assembled templates")

# Inline patches omit bytes already present in the Steam executable.
# Tests.exe additionally verifies the complete result on a local install.
def check_inline(rva, code, size):
    image = code.ljust(size, b"\x90")
    for i, value in enumerate(image):
        if edits.get(rva - 0xc00 + i, value) != value:
            raise ValueError(f"Inline patch mismatch at {rva+i:x}")

check_inline(0xc953ca, flags[:-1], 73)  # Test return replaced by the original epilogue.
check_inline(0x12aed30, assemble("order", 0, {}), 140)
print("PASS transfer routines, branch fixups, inline edits and x64 stack unwind record")
