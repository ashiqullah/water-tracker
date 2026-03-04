import { Component, OnInit } from '@angular/core';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminUsersApiService, UserAdminDto } from '../../core/services/admin-users-api.service';

@Component({
  selector: 'app-admin-users',
  templateUrl: './admin-users.component.html',
  styleUrls: ['./admin-users.component.scss']
})
export class AdminUsersComponent implements OnInit {
  loading = false;
  error = '';

  users: UserAdminDto[] = [];

  form = this.fb.group({
    search: ['']
  });

  constructor(private fb: FormBuilder, private api: AdminUsersApiService, private router: Router) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.loading = true;
    this.error = '';

    const search = this.form.value.search ?? '';

    this.api.list(search).subscribe({
      next: (data) => (this.users = data),
      error: (err) => (this.error = err?.error ?? 'Failed to load users'),
      complete: () => (this.loading = false)
    });
  }

  viewUser(u: UserAdminDto) {
    this.router.navigate(['/admin/users', u.id]);
  }

  toggleActive(u: UserAdminDto) {
    const newVal = !u.isActive;

    this.api.setActive(u.id, newVal).subscribe({
      next: () => (u.isActive = newVal),
      error: (err) => (this.error = err?.error ?? 'Failed to update user')
    });
  }

  deleteUser(u: UserAdminDto) {
    if (!confirm(`Delete user ${u.email}? This will also delete their water intake records.`)) return;

    this.api.delete(u.id).subscribe({
      next: () => (this.users = this.users.filter(x => x.id !== u.id)),
      error: (err) => (this.error = err?.error ?? 'Failed to delete user')
    });
  }
}