// 출석 상태를 불러오고 저장하는 저장소의 약속
public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없거나 깨져 있으면 0칸·날짜 없음을 돌려준다
    AttendanceRecord Load();

    // 출석 상태를 저장한다
    void Save(AttendanceRecord record);
}
