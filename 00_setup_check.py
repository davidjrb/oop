\
"""
00_setup_check.py
Quick sanity check that your offline Python environment works.
"""
import sys
import platform
from pathlib import Path

def main() -> None:
    print("Python:", sys.version.replace("\n", " "))
    print("Executable:", sys.executable)
    print("Platform:", platform.platform())
    print("Current folder:", Path.cwd())

    print("\nQuick tips:")
    print("- Run scripts:  python 02_class_basics.py")
    print("- Start REPL:    python")
    print("- Better REPL:   ipython  (if installed)")
    print("- Offline help:  python -m pydoc collections")
    print("- help():        python then  help(str)")

if __name__ == "__main__":
    main()
