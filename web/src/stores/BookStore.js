import { ref, reactive, computed } from 'vue';
import { defineStore } from 'pinia';
import api from '../axios';

export const useBookStore = defineStore('books', () => {
    const loading = ref(false);
    const error = ref(null);
    const books = ref([]);
    const book = ref('');
    const ownListings = ref([]);



    async function getAllBooks() {
        loading.value = true;
        try {
            const res = await api.get('BooksIndex');
            books.value = res.data.books;
            console.log('number of books ', books.value.length);
        } catch(err) {
            error.value = err.response?.data?.message || 'failed to get books index';
        } finally {
            loading.value = false;
        }
    }

    async function postBook(payload) {
        loading.value = true;
        try {
            const res = await api.post('storeBook', payload);
            book.value = res.data.book;
            return res.data.book;
            console.log('book value ' + res);
        } catch(err) {
            error.value = err.response?.data?.message || 'failed to store value';
            throw err;
        } finally {
            loading.value = false;
        }
    }

    async function deleteBook(id) {
        loading.value = true;
        try {
            const res = await api.delete(`deleteBook/${id}`);
            return;
        } catch(err) {
            error.value = err.response?.data?.message || 'failed todelete book';
        } finally {
            loading.value = false;
        }
    }

    async function myListings() {
        loading.value = true;
        try {
            const res = await api.get('myListings');
            ownListings.value = res.data.books;
        } catch(err) {
            error.value = err.response?.data?.message || 'failed to get my listings';
        } finally {
            loading.value = false;
        }
    }

    return {
        loading,
        error,
        books,
        book,
        ownListings,
        getAllBooks,
        postBook,
        deleteBook,
        myListings,
    };
});