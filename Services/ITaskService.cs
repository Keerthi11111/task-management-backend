using Day4WebApi.Dtos;

namespace Day4WebApi.Services;

public interface ITaskService
{
    List<TaskDetailsDto> GetAll();

    TaskDetailsDto? GetById(int id);

    TaskDetailsDto Create(TaskCreateDto dto);

    TaskDetailsDto? Update(int id, TaskUpdateDto dto);

    bool Delete(int id);
}
