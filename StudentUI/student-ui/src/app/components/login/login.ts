import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {

  username = '';
  password = '';
  message = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login(): void {

    this.authService.login(this.username, this.password)
      .subscribe({

        next: (response) => {

          localStorage.setItem('token', response.token);

          this.message = 'Login successful!';

          console.log('Token saved');

          // Go to Student page
          this.router.navigate(['/students']);

        },

        error: (error) => {

          console.error(error);

          this.message = 'Invalid username or password';

        }

      });
  }
}