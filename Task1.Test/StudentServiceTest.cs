using Moq;
using Task1.Business.Services;
using Task1.Data.Interfaces;
using Task1.Data.Models;

namespace Task1.Test
{
    public class StudentServiceTest
    {
        private readonly Mock<IStudentRepository> _repoMock;
        private readonly StudentService _service;

        public StudentServiceTest()
        {
            _repoMock = new Mock<IStudentRepository>();
            _service = new StudentService(_repoMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnStudent_WhenExists()
        {
            var student = new Student { Id = 1, Name = "John" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("John", result!.Name);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnListOfStudents()
        {
            var students = new List<Student> {
            new Student { Id = 1, Name = "A" },
            new Student { Id = 2, Name = "B" }
        };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(students);

            var result = await _service.GetAllAsync();

            Assert.NotEmpty(result);
            Assert.Equal(2, ((List<Student>)result).Count);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddStudent_AndSaveChanges()
        {
            var student = new Student { Id = 1, Name = "Test" };

            var result = await _service.CreateAsync(student);

            _repoMock.Verify(r => r.AddAsync(student), Times.Once);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
            Assert.Equal(student, result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnFalse_WhenNotExists()
        {
            _repoMock.Setup(r => r.ExistsAsync(It.IsAny<int>())).ReturnsAsync(false);

            var result = await _service.UpdateAsync(new Student { Id = 1, Name = "X" });

            Assert.False(result);
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnTrue_WhenExists()
        {
            var student = new Student { Id = 1, Name = "Updated" };
            _repoMock.Setup(r => r.ExistsAsync(student.Id)).ReturnsAsync(true);

            var result = await _service.UpdateAsync(student);

            Assert.True(result);
            _repoMock.Verify(r => r.UpdateAsync(student), Times.Once);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenNotExists()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                     .ReturnsAsync((Student)null);
            var result = await _service.DeleteAsync(1);
            Assert.False(result);
            _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Student>()), Times.Never);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenExists()
        {
            var student = new Student { Id = 1, Name = "Test" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);
            _repoMock.Setup(r => r.DeleteAsync(student)).Returns(Task.CompletedTask);
            _repoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            var result = await _service.DeleteAsync(1);
            Assert.True(result);
            _repoMock.Verify(r => r.DeleteAsync(student), Times.Once);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

    }
}