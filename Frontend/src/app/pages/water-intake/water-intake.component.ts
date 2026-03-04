import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { WaterIntakeApiService, WaterIntakeDto } from '../../core/api/water-intake-api.service';

function todayIso(): string {
  const d = new Date();
  const yyyy = d.getFullYear();
  const mm = String(d.getMonth() + 1).padStart(2, '0');
  const dd = String(d.getDate()).padStart(2, '0');
  return `${yyyy}-${mm}-${dd}`;
}

@Component({
  selector: 'app-water-intake',
  templateUrl: './water-intake.component.html',
  styleUrls: ['./water-intake.component.scss']
})
export class WaterIntakeComponent implements OnInit {
  selectedDate = todayIso();
  items: WaterIntakeDto[] = [];
  totalMl = 0;

  loading = false;
  error = '';

  editingId: string | null = null;
  editAmount = 0;

  createForm = this.fb.group({
    amountMl: [250, [Validators.required, Validators.min(1), Validators.max(20000)]]
  });

  constructor(private fb: FormBuilder, private api: WaterIntakeApiService) {}

  ngOnInit(): void {
    this.load();
  }

  onDateChange(value: string) {
    this.selectedDate = value;
    this.load();
  }

  load() {
    this.loading = true;
    this.error = '';

    this.api.getByDate(this.selectedDate).subscribe({
      next: (data) => {
        this.items = data;
        this.totalMl = data.reduce((sum, x) => sum + x.amountMl, 0);
      },
      error: (err) => (this.error = err?.error ?? 'Failed to load'),
      complete: () => (this.loading = false)
    });
  }

  add() {
    if (this.createForm.invalid) return;

    this.loading = true;
    this.error = '';

    const amountMl = this.createForm.value.amountMl!;
    this.api.create({ date: this.selectedDate, amountMl }).subscribe({
      next: () => this.load(),
      error: (err) => {
        this.error = err?.error ?? 'Failed to add entry';
        this.loading = false;
      }
    });
  }

  startEdit(it: WaterIntakeDto) {
    this.editingId = it.id;
    this.editAmount = it.amountMl;
  }

  cancelEdit() {
    this.editingId = null;
    this.editAmount = 0;
  }

  saveEdit(it: WaterIntakeDto) {
    if (this.editAmount <= 0) {
      this.error = 'Amount must be > 0';
      return;
    }

    this.loading = true;
    this.error = '';

    this.api.update(it.id, { date: this.selectedDate, amountMl: this.editAmount }).subscribe({
      next: () => {
        this.editingId = null;
        this.load();
      },
      error: (err) => {
        this.error = err?.error ?? 'Failed to update';
        this.loading = false;
      }
    });
  }

  remove(it: WaterIntakeDto) {
    if (!confirm('Delete this entry?')) return;

    this.loading = true;
    this.error = '';

    this.api.delete(it.id).subscribe({
      next: () => this.load(),
      error: (err) => {
        this.error = err?.error ?? 'Failed to delete';
        this.loading = false;
      }
    });
  }
}