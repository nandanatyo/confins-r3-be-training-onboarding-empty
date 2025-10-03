import { Component } from '@angular/core';
import { Category } from '../category.component';

@Component({
  selector: 'app-add-category',
  templateUrl: './add-category.component.html',
  styleUrls: ['./add-category.component.css']
})
export class AddCategoryComponent {
  categoryName: string = '';
  isParent: boolean = true;
  parentId: number | null = null;

  constructor(private categoryService: Category) { }

  //Fungsi buat add kategori
  onAddCategory(): void {
    if (this.categoryName.trim()) {
      this.categoryService.addCategory(this.categoryName, this.isParent, this.parentId).subscribe(
        response => {
          console.log('Category added successfully', response);
          alert('Category added successfully!');
        },
        error => {
          console.error('Error adding category', error);
          alert('Failed to add category.');
        }
      );
    } else {
      alert('Please enter a category name.');
    }

  }

}
