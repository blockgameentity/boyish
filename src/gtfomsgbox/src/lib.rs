use std::ffi::CStr;

use winapi::ctypes::c_int;
use winapi::shared::minwindef::{BOOL, DWORD, HINSTANCE, LPVOID, TRUE, UINT};
use winapi::shared::windef::HWND;
use winapi::um::winnt::{DLL_PROCESS_ATTACH, DLL_PROCESS_DETACH, LPCSTR};

#[no_mangle]
#[allow(non_snake_case, unused_variables)]
extern "system" fn DllMain(dll_module: HINSTANCE, call_reason: DWORD, reserved: LPVOID) -> BOOL {
    match call_reason {
        DLL_PROCESS_ATTACH => {
            crochet::enable!(messageboxa_hook).expect("Could not enable messageboxa hook")
        }
        DLL_PROCESS_DETACH => {
            crochet::disable!(messageboxa_hook).expect("Could not disable messageboxa hook")
        }
        _ => {}
    }

    return TRUE;
}

fn lpcstr_to_string(lpcstr: *const i8) -> String {
    if lpcstr.is_null() {
        return String::new();
    }

    unsafe {
        return CStr::from_ptr(lpcstr)
            .to_str()
            .unwrap_or("")
            .to_string();
    }
}

#[crochet::hook("user32.dll", "MessageBoxA")]
fn messageboxa_hook(hwnd: HWND, text: LPCSTR, caption: LPCSTR, u_type: UINT) -> c_int {
    if lpcstr_to_string(text).contains("Steam must be running and you must own")
    {
        return 0;
    }

    return call_original!(hwnd, text, caption, u_type);
}