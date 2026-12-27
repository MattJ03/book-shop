import { ref, reactive, computed } from 'vue';
import { defineStore } from 'pinia';
import api from '../axios';

export const useBookStore = defineStore('books', () => {
    const loading = ref(false);
    const error = ref(null);
    const books = ref([]);
    const book = ref('');



    async function getAllBooks() {
        loading.value = true;
        try {
            const res = await api.get('booksIndex');
            books.value = res.data.books;
        } catch(err) {
            error.value = err.response?.data?.message || 'failed to get books index';
        } finally {
            loading.value = false;
        }
    }

    return {
        loading,
        error,
        books,
        book,
        getAllBooks
    };
});