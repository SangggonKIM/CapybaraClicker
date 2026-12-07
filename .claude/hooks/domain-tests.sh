#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 변경에 4.Domain 파일이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 끝내 Claude가 멈추지 못하게 한다.
# jq 같은 별도 도구 없이 bash, git, awk, grep만 쓴다.

NOTICE="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 테스트 결과 JSON에서 실패한 테스트의 이름과 메시지를 한 줄씩 뽑는다. (표준 입력으로 받는다)
parse_failures() {
    awk '
        /"fullName"[[:space:]]*:/ {
            name = $0
            sub(/^[^:]*:[[:space:]]*"/, "", name)
            sub(/",?[[:space:]]*$/, "", name)
        }
        /"status"[[:space:]]*:/ {
            status = $0
            sub(/^[^:]*:[[:space:]]*"/, "", status)
            sub(/",?[[:space:]]*$/, "", status)
        }
        /"message"[[:space:]]*:/ {
            message = $0
            sub(/^[^:]*:[[:space:]]*/, "", message)
            sub(/,?[[:space:]]*$/, "", message)
            gsub(/^"|"$/, "", message)
            if (status == "Failed") {
                print "- " name ": " message
            }
        }
    '
}

main() {
    # 1단계: Stop 훅 입력에서 stop_hook_active가 true이면 같은 실패로 계속 막히지 않도록 끝낸다.
    local input=""
    if [ ! -t 0 ]; then
        input="$(cat)"
    fi
    if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
        exit 0
    fi

    # 2단계: 프로젝트 폴더로 옮긴다.
    cd "${CLAUDE_PROJECT_DIR:-$(cd "$(dirname "$0")/../.." && pwd)}" || exit 0

    # 3단계: 커밋하지 않은 변경(추적하지 않는 파일 포함)에 4.Domain 파일이 없으면 아무것도 하지 않고 끝낸다.
    if ! git status --porcelain --untracked-files=all -- 'Assets/01_Script' 2>/dev/null \
        | grep -E '4\.Domain/' | grep -Ev '\.meta$' | grep -q .; then
        exit 0
    fi

    # 4단계: 컴파일한다. 컴파일 오류가 있으면 오류를 적고 종료 코드 2로 끝낸다.
    local compile_output compile_status
    compile_output="$(unity recompile 2>&1)"
    compile_status=$?
    if printf '%s\n' "$compile_output" | grep -Eiq '^error[[:space:]]'; then
        {
            echo "컴파일 오류가 있습니다."
            printf '%s\n' "$compile_output" | grep -Ei '^error[[:space:]]'
            echo "$NOTICE"
        } >&2
        exit 2
    fi
    if [ "$compile_status" -ne 0 ]; then
        # 오류 줄 없이 실패하면 에디터에 닿지 못한 것이므로 막지 않고 알리기만 한다.
        echo "unity recompile을 실행하지 못해 테스트를 건너뜁니다: $compile_output" >&2
        exit 1
    fi

    # 5단계: EditMode 테스트를 돌린다.
    local test_output test_status
    test_output="$(unity command test run --mode editor --result-only --timeout 300 2>&1)"
    test_status=$?
    if [ "$test_status" -ne 0 ]; then
        echo "EditMode 테스트를 실행하지 못했습니다: $test_output" >&2
        exit 1
    fi

    # 6단계: 실패한 테스트가 있으면 이름과 메시지를 적고 종료 코드 2로 끝낸다.
    local failures
    failures="$(printf '%s\n' "$test_output" | parse_failures)"
    if [ -n "$failures" ]; then
        {
            echo "실패한 EditMode 테스트가 있습니다."
            printf '%s\n' "$failures"
            echo "$NOTICE"
        } >&2
        exit 2
    fi

    exit 0
}

# source로 불러오면 함수만 쓰고, 직접 실행하면 main을 돌린다.
if [ "${BASH_SOURCE[0]}" = "$0" ]; then
    main
fi
