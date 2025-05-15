namespace MediaService.Contract.Common.Messages;

public enum HospitalMessage
{
    [Message("Tên bệnh viện đã tồn tại!", "hospital01")]
    HospitalNameExistException,

    [Message("Tạo bệnh viện thành công.", "hospital02")]
    CreateHospitalSuccessfully,
}
