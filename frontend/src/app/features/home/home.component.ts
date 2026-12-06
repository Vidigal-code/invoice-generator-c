import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { FooterComponent } from '../../shared/components/ui/footer/footer.component';
import { NavbarComponent } from '../../shared/components/ui/navbar/navbar.component';

@Component({
  selector: 'app-home',
  imports: [RouterLink, MatButtonModule, MatIconModule, NavbarComponent, FooterComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent {}
