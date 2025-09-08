import { AfterViewInit, Component, Input, OnInit, ViewChild } from '@angular/core';
import { ProductComponent } from '../product.component';
import { GetProductComponent } from '../get-product/get-product.component';
import { ActivatedRoute, Router } from '@angular/router';
import { Category } from '../../category/category.component';
import { CategoriesResObj } from '../../../model/categories-res.obj';
import { ProductResObj } from '../../../model/product-res.obj';

@Component({
  selector: 'app-product-edit',
  templateUrl: './product-edit.component.html',
  styleUrls: ['./product-edit.component.css']
})


export class ProductEditComponent implements OnInit {
  listCategories: CategoriesResObj[] = [];
  listProduct: ProductResObj[] = [];
  productCode: string = '';
  productName: string = '';
  price: number = 0.0;
  categoryId: number | null = null;
  categoryName: string = '';
  isParent: boolean = false;
  parentId: number = 0;
  constructor(
    private productService: ProductComponent,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    //Melakukan Router Parameters untuk mengambil product Code
    const productCode = this.route.snapshot.paramMap.get('productCode')!;

    //Ambil semua product yang ada
    this.productService.getAllProducts().subscribe(
      (response) => {
        this.listProduct = response.ListProductByCategoryIdObj;
        const product = this.listProduct.find(p => p.ProductCode === productCode);
        if (product) {
          this.productCode = product.ProductCode;
          this.productName = product.ProductName;
          this.price = product.Price;
          this.categoryName = product.CategoryName;
          this.categoryId = product.CategoryId;
        } else {
          console.error('Product not found!');
        }
        console.log("category id dari product: " + this.categoryId);
      },
      (error) => {
        console.error('Error loading products:', error);
      }
    );
    
    //Ambil semua kategori
    this.productService.getAllCategories().subscribe(
      (response) => {
        if (response && response.ListCategoryByCategoryIdObj) {
          this.listCategories = response.ListCategoryByCategoryIdObj;
          this.listCategories = this.listCategories.filter(category => category.IsParent == false);

          console.log('Categories loaded:', this.listCategories);
        } else {
          console.error('No categories found in response');
        }
      },
      (error) => {
        console.error('Error loading categories:', error);
      }
    );
  }

  //Fungsi buat Edit kategori
  onEditProduct(): void {
    if (this.productCode.trim()) {
      this.productService.editProduct(this.productCode, this.productName, this.price, this.categoryId).subscribe(
        response => {
          console.log('Product edited successfully', response);
          this.router.navigate(['/']);
        },
        error => {
          console.error('Error edited Product', error);
          alert('Failed to edit Product.');
        }
      );
    } else {
      alert('Please enter a Product Code.');
    }
  }

}
