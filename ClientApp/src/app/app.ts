import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface Product {
  id: number;
  name: string;
  price: number;
  category: string;
  stock: number;
}

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private readonly http = inject(HttpClient);

  products: Product[] = [];
  newProduct = { name: '', price: null as number | null, category: '', stock: null as number | null };
  message = '';
  isSaving = false;
  isDeletingId: number | null = null;
  editingProductId: number | null = null;
  hasLoadedProducts = false;

  ngOnInit(): void {}

  loadProducts(): void {
    this.http.get<Product[]>('/api/products').subscribe({
      next: (products) => {
        this.products = products;
        this.hasLoadedProducts = true;
      },
      error: () => (this.message = 'Ürünler alınamadı. API uygulamasının açık olduğundan emin ol.')
    });
  }

  addProduct(): void {
    if (this.editingProductId !== null) {
      this.updateProduct();
      return;
    }

    const name = this.newProduct.name.trim();
    const price = this.newProduct.price;

    const category = this.newProduct.category.trim();
    const stock = this.newProduct.stock;

    if (!name || !category || price === null || price < 0 || stock === null || stock < 0) {
      this.message = 'Ürün adı, kategori, fiyat ve geçerli stok miktarı gir.';
      return;
    }

    this.isSaving = true;
    this.message = '';

    this.http.post<Product>('/api/products', { name, price, category, stock }).subscribe({
      next: (product) => {
        this.newProduct = { name: '', price: null, category: '', stock: null };
        this.hasLoadedProducts = false;
        this.message = 'Ürün PostgreSQL veritabanına eklendi. Listelemek için Ürünleri Listele butonuna bas.';
        this.isSaving = false;
      },
      error: () => {
        this.message = 'Ürün eklenemedi.';
        this.isSaving = false;
      }
    });
  }

  startEdit(product: Product): void {
    this.editingProductId = product.id;
    this.newProduct = { name: product.name, price: product.price, category: product.category, stock: product.stock };
    this.message = `#${product.id} numaralı ürün güncellenmek üzere forma getirildi.`;
  }

  cancelEdit(): void {
    this.editingProductId = null;
    this.newProduct = { name: '', price: null, category: '', stock: null };
    this.message = '';
  }

  private updateProduct(): void {
    const name = this.newProduct.name.trim();
    const price = this.newProduct.price;
    const category = this.newProduct.category.trim();
    const stock = this.newProduct.stock;

    if (!name || !category || price === null || price < 0 || stock === null || stock < 0 || this.editingProductId === null) {
      this.message = 'Ürün adı, kategori, fiyat ve geçerli stok miktarı gir.';
      return;
    }

    const id = this.editingProductId;
    this.isSaving = true;
    this.message = '';

    this.http.put<void>(`/api/products/${id}`, { name, price, category, stock }).subscribe({
      next: () => {
        this.products = this.products.map((product) => product.id === id ? { id, name, price, category, stock } : product);
        this.cancelEdit();
        this.message = 'Ürün güncellendi.';
        this.isSaving = false;
      },
      error: () => {
        this.message = 'Ürün güncellenemedi.';
        this.isSaving = false;
      }
    });
  }

  deleteProduct(product: Product): void {
    if (!confirm(`"${product.name}" ürünü silinsin mi?`)) {
      return;
    }

    this.isDeletingId = product.id;
    this.message = '';

    this.http.delete<void>(`/api/products/${product.id}`).subscribe({
      next: () => {
        this.products = this.products.filter((item) => item.id !== product.id);
        if (this.editingProductId === product.id) {
          this.cancelEdit();
        }
        this.message = 'Ürün silindi.';
        this.isDeletingId = null;
      },
      error: () => {
        this.message = 'Ürün silinemedi.';
        this.isDeletingId = null;
      }
    });
  }
}
