<template>
    <NavBar></NavBar>
    <div class="container">
        <div class="heading-my-listings-wrapper">
            <span class="total-books-text">Total books:  {{ bookStore.ownListings?.length }}</span>
        </div>
        <div class="listings-row">
            <OwnListing
            v-for="book in bookStore.ownListings"
            :book="book"
            key="book.id"
            ></OwnListing>
        </div>

    </div>
</template>
<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useBookStore } from '../stores/BookStore';
import NavBar from '../components/NavBar.vue';
import OwnListing from '../components/OwnListing.vue';
const loading = ref(false);
const error = ref(null);
const bookStore = useBookStore();


onMounted(async () => {
    await bookStore.myListings();
})
</script>
<style scoped>
.container {
    display: flex;
    flex-direction: column;
    width: 100%;
}
.heading-my-listings-wrapper {
    display: flex;
    flex-direction: row;
    align-items: center;
    width: 50%;
    margin-top: 120px;
    height: 120px;
    border-radius: 10px;
    background-color: #8F7258;
    gap: 30px;
}
.total-books-text {
    display: flex;
    width: 100%;
    margin-right: 12px;
    justify-content: end;
    color: #ffffffff;
}
.listings-row {
     display: grid;
    margin-top: 40px;
    grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
    align-items: start;
    gap: 20px;
    padding: 0 16px;
    width: 98%;
}
</style>