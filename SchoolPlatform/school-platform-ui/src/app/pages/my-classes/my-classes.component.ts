import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ClassRoomService } from '../../services/class-room.service';

@Component({
  selector: 'app-my-classes',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './my-classes.component.html'
})
export class MyClassesComponent implements OnInit {
  classes: any[] = [];
  errorMessage = '';

  constructor(
    private classRoomService: ClassRoomService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadClasses();
  }

  loadClasses(): void {
    this.classRoomService.getMyClasses().subscribe({
      next: (data: any[]) => {
        console.log('MY CLASSES:', data);

        this.classes = (data || []).map((c: any) => ({
          id: c.id ?? c.Id ?? 0,
          className: c.className ?? c.ClassName ?? '',
          level: c.level ?? c.Level ?? '',
          schoolYear: c.schoolYear ?? c.SchoolYear ?? '',
          studentCount: c.studentCount ?? c.StudentCount ?? 0
        }));

        console.log('NORMALIZED CLASSES:', this.classes);
        this.cdr.detectChanges();
      },
      error: (error: any) => {
        console.log('MY CLASSES ERROR:', error);
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Error loading classes';
        this.cdr.detectChanges();
      }
    });
  }

  trackByClassId(index: number, item: any): number {
    return item.id;
  }
}