import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { StudentComponent } from "./components/student/student";
import { LoginComponent } from "./components/login/login";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,  StudentComponent, LoginComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('student-ui');
}
