<template>
    <NavBar></NavBar>
    <div class="container">
        <div class="listing-row">
            <BookGrid
            v-for="book in bookStore.books"
            :book="book"
            key="book"
            />
        </div>
    </div>
</template>
<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useBookStore } from '@/stores/BookStore';
import NavBar from '../components/NavBar.vue';
import BookGrid from '../components/BookGrid.vue';

const loading = ref(false);
const error = ref(null);
const bookStore = useBookStore();

onMounted(async () => {
await bookStore.getAllBooks();
});
</script>
<style scoped>
.container {
    display: flex;
    width: 100%;
}
.listing-row {
    display: grid;
    margin-top: 120px;
    grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
    align-items: start;
    gap: 20px;
    padding: 0 30px;
    width: 100%;
}
</style>