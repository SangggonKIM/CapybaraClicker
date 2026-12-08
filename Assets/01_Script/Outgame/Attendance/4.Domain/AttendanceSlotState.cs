// 출석 칸 하나의 상태 세 가지
public enum AttendanceSlotState
{
    // 받음: 이번 주기에 이미 받은 칸
    Claimed,

    // 오늘 받을 칸: 다음 칸이고 오늘 아직 받지 않음
    Ready,

    // 아직: 그 밖의 칸
    Pending
}
