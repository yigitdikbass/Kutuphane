import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StudentService } from '../../services/student.service';
import { StudentListUiComponent } from '../../components/student-list-ui/student-list-ui';

@Component({
  selector: 'app-student-list-page',
  standalone: true,
  imports: [CommonModule, StudentListUiComponent],
  templateUrl: './student-list-page.html'
})
export class StudentListPageComponent implements OnInit {
  students: any[] = [];
  errorMessage: string = '';

  tableColumns = [
    { header: 'Ad', field: 'firstName' },
    { header: 'Soyad', field: 'lastName' },
    { header: 'E-posta', field: 'email' }
  ];

  constructor(private studentService: StudentService) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents() {
    this.studentService.getStudents().subscribe({
      next: (response: any) => {
        this.students = response.data || response;
      },
      error: (err) => {
        console.error('Öğrenciler yüklenirken hata oluştu:', err);
        this.errorMessage = 'Öğrenci listesi alınamadı.';
      }
    });
  }
}