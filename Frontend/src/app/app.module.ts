import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { ReactiveFormsModule } from '@angular/forms';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

import { NavbarComponent } from './components/navbar/navbar.component';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { WaterIntakeComponent } from './pages/water-intake/water-intake.component';

import { AuthInterceptor } from './core/interceptors/auth.interceptor';
import { AdminUsersComponent } from './pages/admin-users/admin-users.component';
import { AdminUserDetailComponent } from './pages/admin-user-detail/admin-user-detail.component';
import { TOKEN_STORAGE } from './core/auth/token-storage';
import { LocalStorageTokenService } from './core/auth/local-storage-token.service';

@NgModule({
  declarations: [
    AppComponent,
    NavbarComponent,
    LoginComponent,
    RegisterComponent,
    WaterIntakeComponent,
    AdminUsersComponent,
    AdminUserDetailComponent
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    ReactiveFormsModule,
    AppRoutingModule
  ],
  providers: [
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },
    { provide: TOKEN_STORAGE, useClass: LocalStorageTokenService }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {}