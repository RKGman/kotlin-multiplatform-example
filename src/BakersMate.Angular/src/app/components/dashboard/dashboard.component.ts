import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { User } from '../../models/auth.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatToolbarModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;
  loggingOut = false;

  constructor(
    private sdk: KotlinSdkService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.currentUser = this.sdk.auth.getCurrentUser();
  }

  async logout(): Promise<void> {
    this.loggingOut = true;

    try {
      await this.sdk.auth.logout();
      this.loggingOut = false;
      this.router.navigate(['/login']);
    } catch (error) {
      this.loggingOut = false;
      console.error('Logout error:', error);
      // Even if logout fails on server, clear local data and redirect
      this.router.navigate(['/login']);
    }
  }
}
