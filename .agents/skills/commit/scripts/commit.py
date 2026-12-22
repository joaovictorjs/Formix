import subprocess
import sys


PROMPT = (
    "commit. Siga rigorosamente todas as regras de Git Commits definidas em AGENTS.md "
    "e retorne apenas as mensagens de commit criadas."
)


def main() -> int:
    cmd = [
        "agy",
        "-p",
        PROMPT,
        "--model",
        "gemini-4-neon-low",
        "--effort",
        "low",
        "--mode",
        "auto",
        "--disable-slash-commands",
    ]

    result = subprocess.run(cmd, text=True, capture_output=True)

    if result.stdout:
        print(result.stdout.strip())

    if result.returncode != 0 and result.stderr:
        print(result.stderr.strip(), file=sys.stderr)

    return result.returncode


if __name__ == "__main__":
    raise SystemExit(main())
