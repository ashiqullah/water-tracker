import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AdminUsersApiService, UserAdminDetailsDto } from '../../core/services/admin-users-api.service';

@Component({
  selector: 'app-admin-user-detail',
  templateUrl: './admin-user-detail.component.html',
  styleUrls: ['./admin-user-detail.component.scss']
})
export class AdminUserDetailComponent implements OnInit {
  user: UserAdminDetailsDto | null = null;
  loading = true;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private api: AdminUsersApiService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.router.navigate(['/admin/users']);
      return;
    }
    this.api.get(id).subscribe({
      next: (data) => (this.user = data),
      error: (err) => {
        this.error = err?.error ?? err?.message ?? 'Failed to load user';
        this.loading = false;
      },
      complete: () => (this.loading = false)
    });
  }

  back(): void {
    this.router.navigate(['/admin/users']);
  }
}
